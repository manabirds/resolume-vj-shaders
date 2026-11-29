/*{
  "DESCRIPTION": "Organic bioluminescent liquid ferrofluid background shader for Resolume Arena",
  "CREDIT": "VJ Shader Lab",
  "ISFVSN": "2.0",
  "CATEGORIES": ["ORGANIC", "LIQUID", "BACKGROUND"],
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.1, "MAX": 3.0 },
    { "NAME": "distortion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 4.0 },
    { "NAME": "audioPulse", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 2.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= scale * 2.5;
    
    float t = TIME * speed * 0.3;
    float audioBoost = audioPulse * 0.4;
    
    vec2 p = uv;
    
    for (int i = 1; i <= 5; i++) {
        float fi = float(i);
        vec2 q = p * (1.0 + audioBoost * 0.3);
        p.x += sin(q.y * fi * viscosity + t + distortion * p.y) / fi;
        p.y += cos(q.x * fi * viscosity - t + distortion * p.x) / fi;
    }
    
    float edge = length(p - uv);
    float d = sin(edge * 3.0 - t * 2.0) * 0.5 + 0.5;
    
    vec3 colA = vec3(0.5, 0.5, 0.5);
    vec3 colB = vec3(0.5, 0.5, 0.5);
    vec3 colC = vec3(1.0, 1.0, 1.0);
    vec3 colD = vec3(0.0, 0.33, 0.67) + vec3(hueShift);
    
    vec3 col = palette(length(p) * 0.15 + hueShift, colA, colB, colC, colD);
    
    float glow = pow(0.03 / (abs(sin(d * 3.14159)) + 0.02), 1.2) * glowIntensity;
    vec3 biolumColor = vec3(0.1, 0.8, 0.9) * glow * (1.0 + audioPulse);
    
    vec3 finalColor = col * (d * 0.8 + 0.2) + biolumColor;
    
    vec2 st = gl_FragCoord.xy / RENDERSIZE.xy;
    float vig = 16.0 * st.x * st.y * (1.0 - st.x) * (1.0 - st.y);
    finalColor *= pow(vig, 0.25);

    gl_FragColor = vec4(finalColor, 1.0);
}