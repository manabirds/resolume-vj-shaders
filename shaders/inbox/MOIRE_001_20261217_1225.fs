/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "laserColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    float audioMod = pow(clamp(max(uAudioFFT, audioHigh), 0.0, 1.0), 2.5);
    
    vec2 offset = vec2(cos(t), sin(t)) * uOffset;
    
    // Pattern 1: Expanding concentric circular rings
    float r = length(uv - offset);
    float wave1 = sin(r * uDensity - t * 3.0);
    
    // Pattern 2: Rotating parallel line grid
    float angle = t * 0.5;
    vec2 rotUV = vec2(
        uv.x * cos(angle) - uv.y * sin(angle),
        uv.x * sin(angle) + uv.y * cos(angle)
    );
    float wave2 = cos(rotUV.x * uDensity + t * 2.0);
    
    // Moire interference product
    float interf = (wave1 + wave2) * 0.5;
    
    // Razor-thin exponential falloff & anti-aliasing
    float laser = exp(-abs(interf) * (uSharpness + audioMod * 10.0));
    float aa = fwidth(interf);
    laser *= smoothstep(0.0, aa * 2.0, abs(interf));
    
    // Concentric dual-center ring
    float r2 = length(uv + offset);
    float wave3 = sin(r2 * uDensity * 0.8 + t * 2.0);
    float laser2 = exp(-abs(wave1 * wave3) * uSharpness * 0.7);
    
    vec3 c1 = vec3(0.5, 0.5, 0.5);
    vec3 c2 = vec3(0.5, 0.5, 0.5);
    vec3 c3 = vec3(1.0, 1.0, 1.0);
    vec3 c4 = vec3(0.1, 0.6, 0.9) + hueShift;
    vec3 tint = c1 + c2 * cos(6.2831853 * (c3 * (r * 2.0 + t * 0.2) + c4));
    
    vec3 col = mix(laserColor.rgb, tint, 0.4) * (laser + laser2 * 0.6) * (1.0 + audioMod * 0.8);
    
    // Black floor clipping
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.03, 0.12, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
