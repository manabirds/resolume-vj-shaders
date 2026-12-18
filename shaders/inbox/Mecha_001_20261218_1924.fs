/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uCoreGlow", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "uReticleAlpha", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float bass = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float ang = atan(uv.y, uv.x);
    
    vec2 lightPos = vec2(cos(t * 2.0), sin(t * 2.0)) * 0.35;
    vec3 lightDir = normalize(vec3(lightPos - uv, 0.4));
    
    float gear1 = abs(r - 0.38) - 0.02;
    float teeth1 = sin(ang * 16.0 + t * 3.0) * 0.015;
    float dGear1 = smoothstep(0.01, 0.0, gear1 - teeth1);
    
    float gear2 = abs(r - 0.52) - 0.025;
    float teeth2 = sin(ang * 24.0 - t * 2.5) * 0.015;
    float dGear2 = smoothstep(0.01, 0.0, gear2 - teeth2);
    
    vec3 norm = normalize(vec3(uv * 2.0, 0.6));
    float spec = pow(max(dot(reflect(-lightDir, norm), vec3(0.0, 0.0, 1.0)), 0.0), 16.0);
    
    vec3 metal = vec3(0.5, 0.55, 0.6) * (dGear1 + dGear2) * (0.6 + spec * 1.5);
    
    float coreR = 0.16 + bass * 0.05;
    float core = smoothstep(0.02, 0.0, abs(r - coreR));
    float corePlasma = (0.025 / (abs(r - coreR * 0.7) + 0.02)) * uCoreGlow;
    vec3 coreCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.1, 1.0, 0.6), sin(t * 3.0) * 0.5 + 0.5);
    
    vec2 ruv = rot(t) * uv;
    float crosshairs = smoothstep(0.003, 0.0, abs(ruv.x)) * step(r, 0.6) * step(0.1, r) +
                       smoothstep(0.003, 0.0, abs(ruv.y)) * step(r, 0.6) * step(0.1, r);
    float reticleRing = smoothstep(0.005, 0.0, abs(r - 0.28)) * step(0.2, fract(ang * 4.0 / 6.2831853));
    vec3 reticleCol = vec3(1.0, 0.2, 0.3) * (crosshairs + reticleRing) * uReticleAlpha;
    
    vec3 col = metal + coreCol * (core + corePlasma) + reticleCol;
    col = (col * (2.51 * col + 0.03)) / (col * (2.43 * col + 0.59) + 0.14);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
