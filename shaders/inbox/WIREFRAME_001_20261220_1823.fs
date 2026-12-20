/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Wireframe neon grid terrain with horizon glow",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uGridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "uMountainHeight", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uHorizonGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    
    float horizonY = -0.1;
    if (uv.y < horizonY) {
        float depth = 1.0 / max(horizonY - uv.y, 0.001);
        vec2 p = vec2(uv.x * depth, depth);
        
        float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
        p.y -= loopProgress * 10.0;
        
        float mountain = sin(p.x * 0.5) * cos(p.y * 0.2) * uMountainHeight * abs(p.x * 0.3);
        mountain += pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5) * 0.5;
        p.y += mountain;
        
        vec2 grid = abs(fract(p * uGridDensity - 0.5) - 0.5) / fwidth(p * uGridDensity);
        float line = min(grid.x, grid.y);
        float c = 1.0 - min(line, 1.0);
        
        vec3 gridCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.9, 1.0), smoothstep(0.0, 30.0, depth));
        col = gridCol * c * smoothstep(40.0, 5.0, depth);
        
        float horizonLine = exp(-abs(uv.y - horizonY) * 20.0) * uHorizonGlow;
        col += vec3(0.0, 0.9, 1.0) * horizonLine;
    }
    
    float luma = max(col.r, max(col.g, col.b));
    col = smoothstep(0.02, 0.08, luma) * (col / max(luma, 0.001));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
