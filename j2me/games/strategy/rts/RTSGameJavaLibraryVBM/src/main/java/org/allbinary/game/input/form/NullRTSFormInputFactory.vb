' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2003 AllBinary 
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

    Public Class NullRTSFormInputFactory
        Public Shared f_SINGLETON As RTSFormInput

        Shared Sub New()
            NullRTSFormInputFactory.f_SINGLETON = New RTSFormInput(BasicGroupFactory.getInstance().f_NONE_ARRAY)
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As RTSFormInput
        Return NullRTSFormInputFactory.f_SINGLETON
        End Function
    End Class

End Namespace

