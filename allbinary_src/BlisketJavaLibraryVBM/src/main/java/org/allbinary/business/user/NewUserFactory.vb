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

    Public Class NewUserFactory
    

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As UserInterface
        Return New User()
        End Function
    

        Public Shared Overloads Function getInstance(ByVal transformInfoInterface_ As TransformInfoInterface) As UserInterface
        Dim httpTransformInfoInterface As TransformInfoHttpInterface = CType(transformInfoInterface_, TransformInfoHttpInterface)
        Dim httpServletRequest As HttpServletRequest = CType(httpTransformInfoInterface.getPageContext().getRequest(), HttpServletRequest)
        Dim hashMap As HashMap = New RequestParams(httpServletRequest).toHashMap()
        Dim role As String = CType(httpTransformInfoInterface.getPropertiesHashMap().[get](JString.toString(UserRoleData.f_NAME)), String)
        hashMap.put(JString.toString(UserRoleData.f_NAME), role)
        Return CreateUserFactory.getInstance(hashMap)
        End Function
    

        Public Shared Overloads Function getInstance(ByVal httpServletRequest As HttpServletRequest, ByVal propertiesHashMap As HashMap) As UserInterface
        If propertiesHashMap IsNot Nothing Then
            Dim requestHashMap As HashMap = New RequestParams(httpServletRequest).toHashMap()
            Dim roleString As String = CType(propertiesHashMap.[get](JString.toString(UserRoleData.f_NAME)), String)
            requestHashMap.put(JString.toString(UserRoleData.f_NAME), roleString)
            Return CreateUserFactory.getInstance(requestHashMap)
        Else
            Throw JR.toThrow(New JException("Null HashMap"))
        End If
        End Function
    End Class

End Namespace

