/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audio = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float horizonY = 0.05;

    vec3 col = vec3(0.0);
    float dy = horizonY - uv.y;

    if (dy > 0.005) {
        vec2 p = vec2(uv.x, 1.0) / dy;
        p.y -= t * 4.0;
        
        float sideDist = abs(uv.x) * 2.2;
        float mountain = sin(p.x * 1.5) * cos(p.y * 0.4) * uMountainHeight * smoothstep(0.1, 0.8, sideDist);
        p.y += mountain * 2.0;

        vec2 grid = fract(p * uGridDensity * 0.5);
        vec2 f = abs(grid - 0.5);
        float lineDist = min(f.x, f.y);
        
        float lineIntensity = smoothstep(0.08, 0.0, lineDist) * smoothstep(0.0, 0.1, dy);
        float depthFade = clamp(1.5 / (p.y * 0.15 + 1.0), 0.0, 1.0);
        
        vec3 lineColor = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), smoothstep(0.1, 0.7, sideDist));
        col = lineColor * lineIntensity * depthFade * (1.2 + audio * 1.5);
    }

    float horizonBloom = 0.008 / (abs(uv.y - horizonY) + 0.015) * uHorizonGlow;
    col += vec3(0.0, 0.6, 1.0) * horizonBloom;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), alpha);
}
