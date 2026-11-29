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
    

        Public Sub New(ByVal transformInfoInterface As TransformInfoInterface)
            MyBase.New(transformInfoInterface)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface As TransformInfoInterface, ByVal abPath As AbPath)
            MyBase.New(transformInfoInterface, abPath)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface As TransformInfoInterface, ByVal node As Node)
            MyBase.New(transformInfoInterface, node)
        
        End Sub
    

        Public Sub New(ByVal transformInfoInterface As TransformInfoInterface, ByVal categoryPropertiesHashMap As HashMap)
            MyBase.New(transformInfoInterface, categoryPropertiesHashMap)
        
        End Sub
    

        Public Overloads Overrides Sub initPath()
        Dim transformInfoHttpStoreInterface As TransformInfoHttpStoreInterface = CType(Me.f_transformInfoInterface, TransformInfoHttpStoreInterface)
        Dim storeFrontInterface As StoreFrontInterface = StoreFrontFactory.getInstance(transformInfoHttpStoreInterface.getStoreName())
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(storeFrontInterface.getName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_THEMEPATH)
        Dim abPath As AbPath = New AbPath(JR.toString(stringBuffer), StringUtil.getInstance().f_EMPTY_STRING)
        Dim httpServletRequest As HttpServletRequest = CType(transformInfoHttpStoreInterface.getPageContext().getRequest(), HttpServletRequest)
        Me.f_webAppAbPath = New AbPath(JR.str(httpServletRequest.getContextPath()) & JR.str(JR.toString(abPath)), StringUtil.getInstance().f_EMPTY_STRING)
        Me.setRootFilePath(New AbPath(JR.str(URLGLOBALS.getMainPath()) & JR.str(JR.toString(abPath)), StringUtil.getInstance().f_EMPTY_STRING))
        End Sub
    End Class

End Namespace

