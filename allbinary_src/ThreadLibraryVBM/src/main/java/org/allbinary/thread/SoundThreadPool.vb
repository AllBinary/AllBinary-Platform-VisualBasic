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

    Public Class SoundThreadPool
        Public Shared f_instance As ThreadPool

        Shared Sub New()
            SoundThreadPool.f_instance = New ThreadPool("Sound", 1, ThreadPool.f_NORMAL_PRIORITY)
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ThreadPool
        Return SoundThreadPool.f_instance
        End Function
    End Class

End Namespace

