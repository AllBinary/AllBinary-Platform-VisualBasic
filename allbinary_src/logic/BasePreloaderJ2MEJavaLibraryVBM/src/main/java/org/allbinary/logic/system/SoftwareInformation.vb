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

    Public Class SoftwareInformation
        Public f_name As String
        Public f_shortName As String
        Public f_version As String
    

        Public Sub New(ByVal name As String, ByVal version As String, ByVal shortName As String)
        Me.f_name = name
        Me.f_version = version
        Me.f_shortName = JR.toString(New StringMaker().append(shortName).append(KotlinUtil.getShortName()))
        End Sub
    

        Public Overridable Overloads Function getName() As String
        Return Me.f_name
        End Function
    

        Public Overridable Overloads Function getVersion() As String
        Return Me.f_version
        End Function
    

        Public Overridable Overloads Function toShortString() As String
        Return Me.f_shortName
        End Function
    

        Public Overrides Function ToString() As String
        Dim NAME As String = "Name: "
        Dim VERSION As String = "Version: "
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(NAME)
        stringBuffer.append(Me.getName())
        stringBuffer.append(CommonSeps.getInstance().f_SPACE)
        stringBuffer.append(VERSION)
        stringBuffer.append(Me.getVersion())
        Return JR.toString(stringBuffer)
        End Function
    End Class

End Namespace

