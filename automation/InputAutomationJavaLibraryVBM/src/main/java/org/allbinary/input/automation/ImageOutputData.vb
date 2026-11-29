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

    Public Class ImageOutputData
        Public Shared f_SAVE_PATH As String

        Shared Sub New()
            ImageOutputData.f_SAVE_PATH = JR.toString(New StringMaker().append(JSystem.getProperty("user.dir")).appendchar(FilePathData.getInstance().f_SEPARATORCHAR).append("saves").appendchar(FilePathData.getInstance().f_SEPARATORCHAR))
        End Sub
    

        Public Sub New()
        End Sub
    End Class

End Namespace

