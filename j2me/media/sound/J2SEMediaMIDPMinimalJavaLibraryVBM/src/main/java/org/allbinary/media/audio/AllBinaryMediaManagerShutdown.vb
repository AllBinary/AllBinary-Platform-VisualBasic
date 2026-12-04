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

    Public Class AllBinaryMediaManagerShutdown
        Public Shared f_instance As AllBinaryMediaManagerShutdown

        Shared Sub New()
            AllBinaryMediaManagerShutdown.f_instance = New AllBinaryMediaManagerShutdown()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub shutdown(ByVal soundsFactoryInterface_ As SoundsFactoryInterface)
        Dim logUtil_ As LogUtil = LogUtil.getInstance()
        Dim commonStrings_ As CommonStrings = CommonStrings.getInstance()
        logUtil_.putF(commonStrings_.f_START, AllBinaryMediaManagerShutdown.f_instance, "shutdown")
        AllBinaryMediaManager.shutdown(soundsFactoryInterface_)
        End Sub
    End Class

End Namespace

