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

    Public Class DirectoryOrIncludeFileExtensionBooleanFileVisitor
        Inherits IncludeFileExtensionsBooleanFileVisitor
        Public f_includesString As String
    

        Public Sub New(ByVal filterStringBasicArrayList As BasicArrayList)
            MyBase.New(filterStringBasicArrayList)
        
        Me.f_includesString = Nothing
        End Sub
    

        Public Sub New(ByVal filterStringBasicArrayList As BasicArrayList, ByVal includesString As String)
            MyBase.New(filterStringBasicArrayList)
        
        Me.f_includesString = includesString
        End Sub
    

        Public Overloads Overrides Function visit(ByVal file_ As AbFile) As Object
        If file_.isDirectory() Then
            Return True
        End If
        If (Me.f_includesString Is Nothing) OrElse (JString.indexOf(file_.getAbsolutePath(), Me.f_includesString) >= 0) Then
            Return MyBase.visit(file_)
        Else
            Return False
        End If
        End Function
    End Class

End Namespace

