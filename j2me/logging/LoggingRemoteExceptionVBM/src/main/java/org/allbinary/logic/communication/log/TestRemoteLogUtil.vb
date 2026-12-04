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

    Public Class TestRemoteLogUtil
        Public Const f_PATH As String = ("G:" & "\" & "mnt" & "\" & "bc" & "\" & "mydev" & "\" & "work" & "\" & "allbinary_src" & "\" & "licensing" & "\" & "data" & "\" & "")
    

        Public Sub New()
        Globals.getInstance().init(ClassLoader.getSystemClassLoader(), TestRemoteLogUtil.f_PATH)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        logUtil_.put(commonStrings_.f_EXCEPTION, "Test", "TestClass", New JException("Pretend Exception"))
        End Sub
    

        Public Shared Overloads Sub main(ByVal args As String())
        JR.ignore(New TestRemoteLogUtil())
        End Sub
    End Class

End Namespace

