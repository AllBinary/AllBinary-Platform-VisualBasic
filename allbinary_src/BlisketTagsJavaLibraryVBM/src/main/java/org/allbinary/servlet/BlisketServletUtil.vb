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

    Public Class BlisketServletUtil
        Public Shared f_instance As BlisketServletUtil

        Shared Sub New()
            BlisketServletUtil.f_instance = New BlisketServletUtil()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As BlisketServletUtil
        Return BlisketServletUtil.f_instance
        End Function
    

        Public Overridable Overloads Sub init(ByVal request As HttpServletRequest)
        Dim urlGlobals_ As AppUrlGlobals = New AppUrlGlobals()
        urlGlobals_.setWebappPath(request.getServletContext().getRealPath(AbPathData.getInstance().f_SEPARATOR))
        URLGLOBALS.init(urlGlobals_)
        WebappClassLoaderInfo.setLoader(ClassLoader.getSystemClassLoader())
        End Sub
    End Class

End Namespace

