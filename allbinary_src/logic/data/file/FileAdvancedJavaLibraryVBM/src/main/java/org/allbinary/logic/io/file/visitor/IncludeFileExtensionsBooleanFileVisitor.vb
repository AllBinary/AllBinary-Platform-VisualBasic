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

    Public Class IncludeFileExtensionsBooleanFileVisitor
        Inherits BooleanFileVisitor
    

        Public Sub New(ByVal filterStringBasicArrayList As BasicArrayList)
            MyBase.New(filterStringBasicArrayList)
        
        End Sub
    

        Public Overloads Overrides Function visit(ByVal file_ As AbFile) As Object
        If Me.getFilterStringBasicArrayList().size() = 0 Then
            Return False
        End If
        Return MyBase.visit(file_)
        End Function
    

        Public Overloads Overrides Function visit(ByVal file_ As AbFile, ByVal fileNameString As String) As Object
        Dim fileNameAndExtension As String = file_.getPath()
        If JString.length(fileNameAndExtension) > JString.length(fileNameString) Then
            Dim startIndex As Integer = JString.length(fileNameAndExtension) - JString.length(fileNameString)
            Dim fileName As String = JString.substring(fileNameAndExtension, startIndex)
            If JString.compareTo(fileName, fileNameString) = 0 Then
                Return True
            End If
        End If
        Return False
        End Function
    End Class

End Namespace

