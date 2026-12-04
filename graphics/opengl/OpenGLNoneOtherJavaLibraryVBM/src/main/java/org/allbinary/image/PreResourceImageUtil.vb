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

    Public Class PreResourceImageUtil
        Public Shared f_instance As PreResourceImageUtil

        Shared Sub New()
            PreResourceImageUtil.f_instance = New PreResourceImageUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As PreResourceImageUtil
        Return PreResourceImageUtil.f_instance
        End Function
    

        Public Overridable Overloads Function encapsulate(ByVal image_ As Image) As Image
        Return image_
        End Function
    

        Public Overridable Overloads Sub updateGL(ByVal gl_ As GL, ByVal image_ As Image)
        End Sub
    

        Public Overridable Overloads Sub update(ByVal graphics_ As Graphics, ByVal image_ As Image)
        End Sub
    End Class

End Namespace

