import { FiAlertTriangle, FiSettings, FiUser } from 'react-icons/fi';
import { MdDashboard } from 'react-icons/md';

export const navItems = [
    {
        section: 'Workspace',
        links: [
            {
                to: '/dashboard', label: 'Dashboard', icon: MdDashboard
            },
            {
                to: '/incidents', label: 'Incidents', icon: FiAlertTriangle
            }
        ]
    },
    {
        section: 'Admin',
        links: [
            {
                to: '/users', label: 'Users', icon: FiUser
            },
            {
                to: '/settings', label: 'Settings', icon: FiSettings
            }
        ]
    }
];
