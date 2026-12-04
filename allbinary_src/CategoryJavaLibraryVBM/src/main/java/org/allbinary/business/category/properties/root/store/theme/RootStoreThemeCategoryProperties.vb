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

    Public Class RootStoreThemeCategoryProperties
        Inherits RootStoreCategoryProperties
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface)
            MyBase.New(transformInfoInterface_)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal abPath_ As AbPath)
            MyBase.New(transformInfoInterface_, abPath_)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal node_ As Node)
            MyBase.New(transformInfoInterface_, node_)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface_ As TransformInfoInterface, ByVal categoryPropertiesHashMap As HashMap)
            MyBase.New(transformInfoInterface_, categoryPropertiesHashMap)
        
        End Sub
    

        Public Overloads Overrides Sub initPath()
        Dim transformInfoHttpStoreInterface_ As TransformInfoHttpStoreInterface = CType(Me.f_transformInfoInterface, TransformInfoHttpStoreInterface)
        Dim storeFrontInterface_ As StoreFrontInterface = StoreFrontFactory.getInstance(transformInfoHttpStoreInterface_.getStoreName())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(storeFrontInterface_.getName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_THEMEPATH)
        Dim abPath_ As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        Dim httpServletRequest As HttpServletRequest = CType(transformInfoHttpStoreInterface_.getPageContext().getRequest(), HttpServletRequest)
        Me.f_webAppAbPath = New AbPath(JR.str(httpServletRequest.getContextPath()) & JR.str(JR.toString(abPath_)), StringUtil.getInstance().f_EMPTY_STRING)
        Me.setRootFilePath(New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(JR.toString(abPath_)), StringUtil.getInstance().f_EMPTY_STRING))
        End Sub
    End Class

End Namespace

