/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 },
    { "NAME": "ringDensity", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 },
    { "NAME": "ringColor", "TYPE": "color", "DEFAULT": [0.0, 1.0, 0.85, 1.0] },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [0.8, 0.2, 1.0, 1.0] },
    { "NAME": "lineThickness", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.03 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": -1.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    float sector = 6.2831853 / symmetry;
    float foldedA = abs(mod(a + t * 0.25, sector) - sector * 0.5);
    vec2 p = vec2(cos(foldedA), sin(foldedA)) * r;
    
    vec3 col = vec3(0.0);
    float beat = 1.0 + 0.3 * pow(0.5 + 0.5 * cos(phase * 6.2831853), 3.0) + 0.2 * audioBass;
    
    for (float i = 1.0; i <= 8.0; i++) {
        if (i > ringDensity) break;
        float rad = i * 0.08 * beat;
        float circD = abs(r - rad);
        col += ringColor.rgb * (lineThickness / (circD + lineThickness)) * 0.6;
        
        float polyD = abs(p.x * cos(i) + p.y * sin(i) - rad * 0.8);
        col += accentColor.rgb * (lineThickness / (polyD + lineThickness)) * 0.4;
        
        vec2 flowerP = p - vec2(rad * 0.7, 0.0);
        float flowerD = abs(length(flowerP) - 0.05 * i);
        col += mix(ringColor.rgb, accentColor.rgb, sin(i + t) * 0.5 + 0.5) * (lineThickness / (flowerD + lineThickness * 1.5)) * 0.35;
    }
    
    // Center core flare
    col += ringColor.rgb * (0.015 / (r + 0.02)) * (0.8 + 0.4 * audioHigh);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
