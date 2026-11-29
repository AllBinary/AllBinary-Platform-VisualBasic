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

    Public Class TouchButtonStartResource
        Inherits TouchButtonResource
        Public Shared f_instance As TouchButtonResource

        Shared Sub New()
            TouchButtonStartResource.f_instance = New TouchButtonStartResource()
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchButtonResource
        Return TouchButtonStartResource.f_instance
        End Function
    

        Public Sub New()
            MyBase.New("/touch_button_start_64_by_64.png", "/touch_button_start_hint_64_by_64.png")
        
        End Sub
    End Class

End Namespace

