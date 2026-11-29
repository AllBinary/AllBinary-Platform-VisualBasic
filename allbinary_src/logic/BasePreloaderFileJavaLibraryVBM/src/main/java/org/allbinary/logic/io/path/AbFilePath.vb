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

    Public Class AbFilePath
        Inherits AbPath
    

        Public Sub New(ByVal aPath As String)
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING, StringUtil.getInstance().f_EMPTY_STRING)
        
        Dim pathData As AbPathData = AbPathData.getInstance()
        Dim abPathUtil As PathUtil = PathUtil.getInstance()
        Me.f_schema = Me.getSchema(aPath)
        Me.setName(pathData.getNameFromPath(aPath))
        Me.setPath(abPathUtil.adjust(Me.getPathFromPath(JR.toString(abPathUtil.removeNameFromPath(aPath)))))
        End Sub
    End Class

End Namespace

