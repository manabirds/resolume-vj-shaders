/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Sacred geometry kaleidoscopic polygonal tunnel with vibrant glow and deep spatial perspective.",
  "CREDIT": "VJ Shader Program",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 8.0, "MIN": 3.0, "MAX": 16.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdPolygon(vec2 p, float n, float r) {
    float a = atan(p.x, p.y) + PI;
    float b = 6.28318530718 / n;
    return cos(floor(0.5 + a / b) * b - a) * length(p) - r;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    float r = length(st);
    float angle = atan(st.y, st.x);
    
    // Kaleidoscope symmetry
    float symAngle = 2.0 * PI / floor(symmetry);
    angle = mod(angle, symAngle) - 0.5 * symAngle;
    angle = abs(angle);
    
    // Tunnel perspective coordinates
    vec2 p = vec2(cos(angle), sin(angle)) * r;
    float z = 1.0 / (r * tunnelDepth + 0.05);
    float rot = z * twist * 0.2 + t * 0.3;
    mat2 rotMat = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    p = rotMat * p;
    
    // Wireframe geometry pattern
    float polyN = floor(mix(3.0, 8.0, sin(t * 0.2) * 0.5 + 0.5));
    float d = sdPolygon(p * z, polyN, 0.5);
    float ringPattern = abs(sin(z * ringDensity - t * 2.0 + d * 4.0));
    
    // Fine lines and glowing geometric edges
    float line = smoothstep(0.08, 0.0, abs(d));
    float glow = 0.015 / (abs(sin(d * 10.0 + z * 3.0)) + 0.02);
    
    // Color generation with depth fade
    float hue = fract(hueShift + z * 0.05 + t * 0.05);
    vec3 col = hsv2rgb(vec3(hue, 0.8, 1.0));
    
    // Combine patterns with luminous energy
    vec3 finalColor = col * (line * 2.0 + ringPattern * 0.5 + glow * glowIntensity);
    float fog = smoothstep(20.0, 2.0, z); // Deep black core and outer falloff
    finalColor *= fog * smoothstep(0.02, 0.15, r);
    
    // Highlight compression for safety
    finalColor = finalColor / (1.0 + finalColor);
    
    gl_FragColor = vec4(finalColor, 1.0);
}