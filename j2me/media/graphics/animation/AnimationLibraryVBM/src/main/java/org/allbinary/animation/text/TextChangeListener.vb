' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class TextChangeListener
        Public Shared f_instance As TextChangeListener

        Shared Sub New()
            TextChangeListener.f_instance = New TextChangeListener()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As TextChangeListener
        Return TextChangeListener.f_instance
        End Function
    

        Public Overridable Overloads Sub onMeasure()
        End Sub
    End Class

End Namespace

