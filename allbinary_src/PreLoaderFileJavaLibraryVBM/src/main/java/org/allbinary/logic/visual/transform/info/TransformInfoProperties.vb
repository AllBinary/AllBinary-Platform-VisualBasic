' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Class TransformInfoProperties
        Public f_name As String
        Public f_label As String
        Public f_description As String
        Public f_objectFileName As String
        Public f_objectConfigFileName As String
        Public f_templateFileName As String
    

        Public Sub New(ByVal name As String, ByVal label As String, ByVal description As String, ByVal objectFileName As String, ByVal objectConfigFileName As String, ByVal templateFileName As String)
        Me.f_name = name
        Me.f_label = label
        Me.f_description = description
        Me.f_objectFileName = objectFileName
        Me.f_templateFileName = templateFileName
        Me.f_objectConfigFileName = objectConfigFileName
        End Sub
    

        Public Overridable Overloads Sub setName(ByVal value As String)
        Me.f_name = value
        End Sub
    

        Public Overridable Overloads Sub setDescription(ByVal value As String)
        Me.f_description = value
        End Sub
    

        Public Overridable Overloads Sub setViewFile(ByVal value As String)
        Me.f_objectFileName = value
        End Sub
    

        Public Overridable Overloads Sub setTemplateFile(ByVal value As String)
        Me.f_templateFileName = value
        End Sub
    

        Public Overridable Overloads Sub setObjectConfigFile(ByVal value As String)
        Me.f_objectConfigFileName = value
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getLabel() As String
        Return Me.f_label
        End Function
    

        Public Overridable Overloads Function getDescription() As String
        Return Me.f_description
        End Function
    

        Public Overridable Overloads Function getViewFile() As String
        Return Me.f_objectFileName
        End Function
    

        Public Overridable Overloads Function getTemplateFile() As String
        Return Me.f_templateFileName
        End Function
    

        Public Overridable Overloads Function getObjectConfigFile() As String
        Return Me.f_objectConfigFileName
        End Function
    End Class

End Namespace

