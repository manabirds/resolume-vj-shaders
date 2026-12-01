/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Vibrant swirling neon plasma vortex background.",
  "CREDIT": "VJ Shader",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "swirlDensity", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "warpStrength", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float fbm(vec2 p, float t) {
    float f = 0.0;
    float w = 0.5;
    for (int i = 0; i < 4; i++) {
        f += w * (sin(p.x * 2.0 + t) * cos(p.y * 2.0 - t));
        p = p * 2.1 + vec2(t * 0.3, -t * 0.2);
        w *= 0.5;
    }
    return f;
}

void main() {
    vec2 st = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.5;
    
    float dist = length(st);
    float angle = atan(st.y, st.x);
    
    // Swirl warp
    angle += dist * swirlDensity - t;
    vec2 q = vec2(cos(angle), sin(angle)) * dist;
    
    // Domain warping
    vec2 v;
    v.x = fbm(q * warpStrength + vec2(0.0, 0.0), t);
    v.y = fbm(q * warpStrength + vec2(5.2, 1.3), t);
    
    vec2 r;
    r.x = fbm(q + 4.0 * v + vec2(1.7, 9.2), t * 1.2);
    r.y = fbm(q + 4.0 * v + vec2(8.3, 2.8), t * 1.2);
    
    float f = fbm(q + 3.0 * r, t * 0.8);
    
    // Color mixing
    float hue = hueShift + f * 0.6 + dist * 0.2 + t * 0.05;
    float sat = clamp(colorSaturation * (0.8 + 0.4 * f), 0.0, 1.0);
    float val = smoothstep(-0.2, 0.8, f);
    
    vec3 color = hsv2rgb(vec3(fract(hue), sat, val));
    
    // Enhance contrast and glow with rich deep shadows
    color = pow(color, vec3(1.5));
    color *= (f * 1.5 + 0.2) * glowIntensity;
    
    // Soft vignette to keep edges contained
    color *= smoothstep(1.2, 0.2, dist);
    
    // Compression to avoid pure whiteout
    color = color / (1.0 + color * 0.3);
    
    gl_FragColor = vec4(color, 1.0);
}