/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "LABEL": "Sacred Mandala Tunnel",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "fractalDepth", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "zoomSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed;
    
    float angle = atan(st.y, st.x);
    float r = length(st);
    
    float n = floor(symmetry);
    float segment = 6.28318530718 / n;
    angle = mod(angle, segment) - segment * 0.5;
    angle = abs(angle);
    
    vec2 p = vec2(cos(angle), sin(angle)) * r;
    float depth = fractalDepth;
    float z = mod(t * zoomSpeed - log(length(p) + 0.001) * depth, 1.0);
    
    vec3 finalColor = vec3(0.0);
    vec2 uv = p * exp(z * 0.8);
    
    float d = 0.0;
    for (int i = 0; i < 4; i++) {
        uv = abs(uv) - 0.15 * (1.0 + pulse * 0.3);
        float a = 0.785398 + t * 0.1;
        mat2 rot = mat2(cos(a), -sin(a), sin(a), cos(a));
        uv = rot * uv;
        d += length(uv);
    }
    
    float ring = sin(15.0 * r - t * 3.0 + pulse * 2.0);
    float lineDist = abs(sin(uv.x * 12.0) * cos(uv.y * 12.0) + ring * 0.2);
    float glow = 0.015 / (lineDist + 0.005);
    glow = pow(glow, 1.2) * glowIntensity;
    
    vec3 baseColor = palette(
        hueShift + r * 0.5 + t * 0.1,
        vec3(0.5, 0.5, 0.5),
        vec3(0.5, 0.5, 0.5),
        vec3(1.0, 1.0, 1.0),
        vec3(0.0, 0.33, 0.67)
    );
    
    finalColor = baseColor * glow;
    finalColor += vec3(0.02 / (r + 0.01)) * palette(hueShift, vec3(0.5), vec3(0.5), vec3(1.0), vec3(0.2, 0.4, 0.6));
    
    float luma = dot(finalColor, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(finalColor, clamp(luma, 0.0, 1.0));
}