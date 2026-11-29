' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class SWTRunnableProcessor
        Inherits SWTProcessor
        Public Shared f_instanceR As SWTRunnableProcessor

        Shared Sub New()
            SWTRunnableProcessor.f_instanceR = New SWTRunnableProcessor()
        End Sub
    

        Public Shared Overloads Function getInstance() As SWTRunnableProcessor
        Return SWTRunnableProcessor.f_instanceR
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overloads Overrides Sub process(ByVal display As EclipseDisplay)
        Me.f_runnable.run()
        End Sub
    End Class

End Namespace

