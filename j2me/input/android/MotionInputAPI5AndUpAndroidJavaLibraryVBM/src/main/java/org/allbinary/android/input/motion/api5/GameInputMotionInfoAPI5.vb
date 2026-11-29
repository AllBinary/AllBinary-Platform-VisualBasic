' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2009 AllBinary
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

    Public Class GameInputMotionInfoAPI5
        Inherits GameInputMotionInfo
        Public Shared f_instance As GameInputMotionInfoAPI5

        Shared Sub New()
            GameInputMotionInfoAPI5.f_instance = New GameInputMotionInfoAPI5()
        End Sub
    

        Public Shared Overloads Function getInstance() As GameInputMotionInfoAPI5
        Return GameInputMotionInfoAPI5.f_instance
        End Function
    

        Public Sub New()
            MyBase.New(JInteger.f_MAX_VALUE, 10)
        
        End Sub
    End Class

End Namespace

