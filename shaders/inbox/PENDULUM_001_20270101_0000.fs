/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polyrhythmic pendulum orbs trace curved harmonic arcs suspended from top-edge pivot points, leaving glowing motion trails against an absolute black void.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    int count = int(uOrbCount + 0.5);
    
    for(int i = 0; i < 20; i++) {
        if(float(i) >= float(count)) continue;
        float fi = float(i);
        float pivotX = mix(-0.6, 0.6, fi / max(uOrbCount - 1.0, 1.0));
        vec2 pivot = vec2(pivotX, 0.5);
        
        float freq = 1.0 + fi * uDetune;
        float angle = sin(t * freq + fi * 0.3) * 0.8;
        float lengthString = 0.7;
        vec2 pos = pivot + lengthString * vec2(sin(angle), -cos(angle));
        
        float dOrb = length(uv - pos);
        float orbGlow = smoothstep(uOrbSize + audio * 0.02, 0.0, dOrb);
        
        vec2 pa = uv - pivot, ba = pos - pivot;
        float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
        float dThread = length(pa - ba * h);
        float threadGlow = smoothstep(0.003, 0.0, dThread) * 0.3;
        
        vec3 orbCol = 0.5 + 0.5 * cos(fi * 0.3 + vec3(0.0, 2.0, 4.0));
        col += orbCol * (orbGlow + threadGlow);
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
