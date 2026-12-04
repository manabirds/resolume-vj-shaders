/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "tunnelScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

mat2 rotate2D(float angle) {
    float s = sin(angle), c = cos(angle);
    return mat2(c, -s, s, c);
}

float sdPolygon(vec2 p, float radius, float sides) {
    float a = atan(p.x, p.y) + PI;
    float r = 2.0 * PI / sides;
    return cos(floor(0.5 + a / r) * r - a) * length(p) - radius;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    // Camera ray construction with center clearance
    float dist = length(uv);
    float angle = atan(uv.y, uv.x);
    
    // Log-polar transformation for infinite tunnel
    float logR = log(dist + 0.0001) * tunnelScale;
    float z = logR - t;
    
    // Apply twist along z
    angle += z * twist + sin(t * 0.5) * pulse;
    
    // Repeat along z
    float zCell = floor(z);
    float zFrac = fract(z) - 0.5;
    
    // Reconstruct local coordinates for polygonal wireframe
    vec2 st = vec2(cos(angle), sin(angle)) * dist * exp(-zFrac * 0.2);
    st *= rotate2D(zCell * 0.2);
    
    // Sacred Geometry Distance Calculation
    float d1 = abs(sdPolygon(st, 0.15 * tunnelScale, floor(complexity))) - 0.003;
    float d2 = abs(sdPolygon(st * rotate2D(PI / complexity), 0.25 * tunnelScale, floor(complexity))) - 0.002;
    float d = min(d1, d2);
    
    // Fog and depth attenuation
    float depthFade = exp(-dist * 1.5);
    float lineGlow = 0.0015 / (abs(d) + 0.0005);
    
    // Color generation based on depth and hueShift
    float hue = fract(hueShift + zCell * 0.08 + t * 0.1);
    vec3 baseColor = hsv2rgb(vec3(hue, 0.85, 1.0));
    
    // Combine glow, pulse, and wireframe
    vec3 finalColor = baseColor * lineGlow * glowIntensity * depthFade;
    finalColor += baseColor * (0.01 / (dist + 0.05)) * pulse; // Center ambient light
    
    // Soft highlight compression
    finalColor = finalColor / (1.0 + finalColor);
    
    gl_FragColor = vec4(finalColor, 1.0);
}