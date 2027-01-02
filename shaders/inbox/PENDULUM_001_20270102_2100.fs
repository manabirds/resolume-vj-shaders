/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic glowing orbs swing from invisible top pivot points on ultra-fine threads, creating synchronized harmonic wave patterns across the upper frame.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 },
    { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 },
    { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed + phase * 6.2831853;
    float aMid = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float pivotX = -0.6 + fi * (1.2 / max(uOrbCount - 1.0, 1.0));
        vec2 pivot = vec2(pivotX, 0.5);
        
        float freq = 1.0 + fi * uDetune;
        float angle = 0.6 * sin(t * freq + fi * 0.4);
        float lengthRod = 0.6;
        
        vec2 orbPos = pivot + vec2(sin(angle), -cos(angle)) * lengthRod;
        
        // Thread SDF
        vec2 pa = uv - pivot, ba = orbPos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float threadDist = length(pa - ba * h);
        float thread = 0.0015 / (threadDist + 0.0005);
        
        // Orb SDF
        float orbDist = length(uv - orbPos);
        float orb = uOrbSize / (orbDist + 0.002);
        
        vec3 orbCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.8, 0.2, 1.0), fi / uOrbCount);
        col += (vec3(0.3, 0.5, 0.8) * thread + orbCol * orb) * (0.8 + aMid * 1.5);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
