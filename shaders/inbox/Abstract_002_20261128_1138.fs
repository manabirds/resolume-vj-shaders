/*{
  "DESCRIPTION": "Bioluminescent organic liquid fluid generator for Resolume Arena.",
  "CREDIT": "VJ Shader Studio",
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "fluidScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.2, "MAX": 3.5 },
    { "NAME": "caustics", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "pulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.4;
    
    vec2 p = uv * fluidScale * 3.0;
    float pulseFactor = 1.0 + sin(t * 3.0) * pulse * 0.25;
    
    float weight = 0.0;
    for (int i = 1; i <= 5; i++) {
        float fi = float(i);
        p.x += sin(fi * p.y * 0.8 + t + fi * 0.5) * (0.6 / fi) * viscosity;
        p.y += cos(fi * p.x * 0.8 + t * 0.8 + fi * 0.3) * (0.6 / fi) * viscosity;
        weight += abs(sin(p.x + p.y)) / fi;
    }
    
    weight = pow(weight, 1.8 - caustics * 0.5) * pulseFactor;
    
    vec3 colA = vec3(0.5, 0.5, 0.5);
    vec3 colB = vec3(0.5, 0.5, 0.5);
    vec3 colC = vec3(1.0, 1.0, 1.0);
    vec3 colD = vec3(hueShift, hueShift + 0.33, hueShift + 0.67);
    
    vec3 baseCol = palette(weight * 0.4 + length(uv) * 0.2, colA, colB, colC, colD);
    
    float highlight = pow(clamp(weight * 0.6, 0.0, 1.0), 3.0);
    vec3 glow = baseCol * weight * glowIntensity;
    vec3 finalCol = glow + vec3(highlight * caustics);
    
    float vignette = smoothstep(1.5, 0.2, length(uv));
    finalCol *= vignette;
    
    float luma = clamp(dot(finalCol, vec3(0.299, 0.587, 0.114)), 0.0, 1.0);
    gl_FragColor = vec4(finalCol, luma);
}