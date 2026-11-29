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

    Public Class ProcessPaintableSingletonFactory
        Public Shared f_SINGLETON As ProcessPaintable

        Shared Sub New()
            ProcessPaintableSingletonFactory.f_SINGLETON = New ProcessPaintable()
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As ProcessPaintable
        Return ProcessPaintableSingletonFactory.f_SINGLETON
        End Function
    End Class

End Namespace

