// Copyright 2015 Max Toro Q.
//
// Licensed under the Apache License, Version 2.0 (the "License");
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
//     http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Xml;

namespace Xcst.Xml;

static class XmlWriterSettingsFactory {

   static readonly Action<XmlWriterSettings, XmlOutputMethod>
   _setOutputMethod;

   static readonly Action<XmlWriterSettings, string>
   _setDocTypePublic;

   static readonly Action<XmlWriterSettings, string>
   _setDocTypeSystem;

   static readonly Action<XmlWriterSettings, string>
   _setMediaType;

#if NET7_0_OR_GREATER
   static readonly Action<XmlWriterSettings, List<XmlQualifiedName>>
   _setCdataSections;
#else
   static readonly FieldInfo
   _cdataSectionsField;
#endif

   static
   XmlWriterSettingsFactory() {

      var settingsType = typeof(XmlWriterSettings);

      _setOutputMethod = (Action<XmlWriterSettings, XmlOutputMethod>)
         Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, XmlOutputMethod>), settingsType.GetProperty(nameof(XmlWriterSettings.OutputMethod), BindingFlags.Instance | BindingFlags.Public)!.GetSetMethod(true)!);

      _setDocTypePublic = (Action<XmlWriterSettings, string>)
         Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, string>), settingsType.GetProperty("DocTypePublic", BindingFlags.Instance | BindingFlags.NonPublic)!.GetSetMethod(true)!);

      _setDocTypeSystem = (Action<XmlWriterSettings, string>)
         Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, string>), settingsType.GetProperty("DocTypeSystem", BindingFlags.Instance | BindingFlags.NonPublic)!.GetSetMethod(true)!);

      _setMediaType = (Action<XmlWriterSettings, string>)
         Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, string>), settingsType.GetProperty("MediaType", BindingFlags.Instance | BindingFlags.NonPublic)!.GetSetMethod(true)!);

#if NET7_0_OR_GREATER
      _setCdataSections = (Action<XmlWriterSettings, List<XmlQualifiedName>>)
         Delegate.CreateDelegate(typeof(Action<XmlWriterSettings, List<XmlQualifiedName>>), settingsType.GetProperty("CDataSectionElements", BindingFlags.Instance | BindingFlags.NonPublic)!.GetSetMethod(true)!);
#elif NETCOREAPP
      _cdataSectionsField = settingsType.GetField("_cdataSections", BindingFlags.Instance | BindingFlags.NonPublic)!;
#else
      _cdataSectionsField = settingsType.GetField("cdataSections", BindingFlags.Instance | BindingFlags.NonPublic)!;
#endif
   }

   public static XmlWriterSettings
   Create(OutputParameters parameters) {

      var settings = new XmlWriterSettings {
         ConformanceLevel = ConformanceLevel.Auto
      };

      if (parameters.Method is { } method
         && method != OutputParameters.Methods.Xml) {

         if (method == OutputParameters.Methods.Html) {
            _setOutputMethod.Invoke(settings, XmlOutputMethod.Html);

         } else if (method == OutputParameters.Methods.Text) {
            _setOutputMethod.Invoke(settings, XmlOutputMethod.Text);
         }
      }

      if (parameters.CdataSectionElements is { Count: > 0 } cdataSecEls) {

         var names = cdataSecEls
            .Select(qn => new XmlQualifiedName(qn.LocalName, qn.NamespaceName))
            .ToList();

#if NET7_0_OR_GREATER
         _setCdataSections.Invoke(settings, names);
#else
         _cdataSectionsField.SetValue(settings, names);
#endif
      }

      if (parameters.DoctypePublic is { } doctPub) {
         _setDocTypePublic.Invoke(settings, doctPub);
      }

      if (parameters.DoctypeSystem is { } doctSys) {
         _setDocTypeSystem.Invoke(settings, doctSys);
      }

      if (parameters.EscapeUriAttributes is { } escapeUriAttrs) {
         settings.DoNotEscapeUriAttributes = !escapeUriAttrs;
      }

      if (parameters.Encoding is { } encoding) {
         settings.Encoding = encoding;
      }

      if (parameters.Indent is { } indent) {
         settings.Indent = indent;
      }

      if (parameters.IndentUnit is { } indentUnit) {
         settings.IndentChars = indentUnit;
      }

      if (parameters.LineEnding is { } lineEnding) {
         settings.NewLineChars = lineEnding;
      }

      if (parameters.MediaType is { } mediaType) {
         _setMediaType.Invoke(settings, mediaType);
      }

      if (parameters.OmitXmlDeclaration is { } omitXmlDecl) {
         settings.OmitXmlDeclaration = omitXmlDecl;
      }

      if (parameters.ByteOrderMark == false) {

         if (settings.Encoding is UTF8Encoding) {
            settings.Encoding = new UTF8Encoding(false);
         }
      }

      if (parameters.SkipCharacterCheck is { } skipCharCheck) {
         settings.CheckCharacters = !skipCharCheck;
      }

      return settings;
   }
}
