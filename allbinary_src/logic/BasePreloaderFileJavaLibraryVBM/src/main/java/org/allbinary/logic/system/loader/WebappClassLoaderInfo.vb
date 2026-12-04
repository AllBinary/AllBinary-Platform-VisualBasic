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

    Public Class WebappClassLoaderInfo
        Public Shared f_classLoader As Object

        Shared Sub New()
            WebappClassLoaderInfo.f_classLoader = NullUtil.getInstance().f_NULL_OBJECT
        End Sub
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Sub setLoader(ByVal classLoader_ As ClassLoader)
        WebappClassLoaderInfo.f_classLoader = classLoader_
        End Sub
    

        Public Shared Overloads Function getLoader() As ClassLoader
        Return CType(WebappClassLoaderInfo.f_classLoader, ClassLoader)
        End Function
    End Class

End Namespace

