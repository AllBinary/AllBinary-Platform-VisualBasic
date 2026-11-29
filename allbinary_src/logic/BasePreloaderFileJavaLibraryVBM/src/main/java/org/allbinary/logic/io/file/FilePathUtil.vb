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

    Public Class FilePathUtil
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function adjust(ByVal path As String) As String
        Dim abPathData As AbPathData = AbPathData.getInstance()
        Dim stringValidationUtil As StringValidationUtil = StringValidationUtil.getInstance()
        Dim filePathData As FilePathData = FilePathData.getInstance()
        If stringValidationUtil.isEmpty(path) Then
            Return filePathData.f_PATH_START
        End If
        path = JString.replace(path, abPathData.f_SEPARATORCHAR, filePathData.f_SEPARATORCHAR)
        Return path
        End Function
    End Class

End Namespace

