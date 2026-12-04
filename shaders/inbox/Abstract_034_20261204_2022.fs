/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Dynamic swirling neon plasma vortex with rich color contrast and 2.5D depth.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "zoom", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "colorSaturation", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.0 }
  ]
}*/

#define PI 3.14159265359

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rotate2D(float angle) {
    float s = sin(angle);
    float c = cos(angle);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;
    
    uv *= zoom;
    float dist = length(uv);
    
    // Angle and vortex twist
    float angle = atan(uv.y, uv.x);
    angle += sin(dist * twist - t * 1.5) * twist;
    
    vec2 st = vec2(cos(angle), sin(angle)) * dist;
    
    // Domain Warped FBM plasma waves
    vec3 finalColor = vec3(0.0);
    float acc = 0.0;
    
    for (float i = 1.0; i <= 8.0; i++) {
        if (i > complexity) break;
        
        st *= rotate2D(t * 0.1 + i);
        vec2 wave = vec2(
            sin(st.x * i + t + sin(st.y * 1.5)),
            cos(st.y * i - t + cos(st.x * 1.5))
        );
        
        st += wave * 0.3;
        float edge = abs(sin(st.x + st.y + t));
        edge = pow(0.015 / (edge + 0.005), 1.2);
        
        // Color variation per layer
        vec3 col = palette(
            length(st) * 0.2 + i * 0.15 + hueShift,
            vec3(0.5, 0.5, 0.5),
            vec3(0.5, 0.5, 0.5),
            vec3(1.0, 1.0, 1.0),
            vec3(0.0, 0.33, 0.67)
        );
        
        finalColor += col * edge;
        acc += edge;
    }
    
    // Saturate and scale color
    finalColor = mix(vec3(dot(finalColor, vec3(0.333))), finalColor, colorSaturation);
    finalColor *= glowIntensity;
    
    // Vignette and center darkening for dynamic contrast
    finalColor *= smoothstep(0.05, 0.4, dist) * smoothstep(2.5, 0.5, dist);
    
    // Compression to avoid pure whiteout
    finalColor = finalColor / (1.0 + finalColor * 0.5);
    
    // Layer 2 output (alpha = 1.0)
    gl_FragColor = vec4(finalColor, 1.0);
}