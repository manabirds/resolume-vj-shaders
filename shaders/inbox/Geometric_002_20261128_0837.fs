/*{
  "DESCRIPTION": "Glowing sacred geometry mandala tunnel overlay for Resolume Arena Layer 3",
  "CREDIT": "VJ Shader",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "tunnelDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "pulseIntensity", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.283185 * (c * t + d));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float r = length(st);
    float a = atan(st.y, st.x);
    
    float pulse = 1.0 + pulseIntensity * sin(TIME * 6.283185 * 2.0);
    float seg = 6.283185 / max(1.0, floor(symmetry));
    a = abs(mod(a + seg * 0.5, seg) - seg * 0.5);
    
    float t = TIME * speed;
    float z = (1.0 / (r * tunnelDepth + 0.001)) + t;
    
    vec2 grid = vec2(z, a * complexity);
    vec2 f = fract(grid) - 0.5;
    
    float d1 = length(f);
    float d2 = abs(cos(grid.x * 3.14159) * sin(grid.y * 3.14159));
    float d = min(d1, d2);
    
    float line = 0.01 / max(0.001, d);
    line = pow(line, 1.3) * glowIntensity * pulse;
    
    float rings = abs(sin(z * 3.14159 * 2.0));
    rings = smoothstep(0.8, 1.0, rings) * glowIntensity;
    
    float intensity = line + rings * 0.5;
    
    vec3 col = palette(z * 0.1 + hueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.0, 0.33, 0.67));
    vec3 finalColor = col * intensity * smoothstep(0.03, 0.2, r);
    
    float luma = clamp(dot(finalColor, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(finalColor, luma);
}