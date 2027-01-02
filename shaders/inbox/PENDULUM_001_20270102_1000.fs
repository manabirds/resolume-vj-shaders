/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous pendulum orbs hang by razor-thin tension threads from top-edge pivots over pure pitch-black emptiness, weaving in and out of hypnotic polyrhythmic wave alignments.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uOrbCount", "TYPE": "float", "DEFAULT": 14.0, "MIN": 6.0, "MAX": 20.0 }, { "NAME": "uDetune", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uOrbSize", "TYPE": "float", "DEFAULT": 0.022, "MIN": 0.008, "MAX": 0.05 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    
    vec3 col = vec3(0.0);
    float midVal = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    for (int i = 0; i < 20; i++) {
        if (float(i) >= uOrbCount) continue;
        float fi = float(i);
        float freq = 1.2 + fi * uDetune;
        float xPos = -0.7 + fi * (1.4 / max(uOrbCount - 1.0, 1.0));
        float yPos = 0.45 - 0.35 * abs(sin(t * freq));
        
        vec2 orbCenter = vec2(xPos, yPos);
        float d = length(uv - orbCenter);
        
        float orbGlow = uOrbSize / (d + 0.002);
        vec3 orbCol = mix(vec3(0.0, 0.8, 1.0), vec3(0.8, 0.2, 1.0), fi / uOrbCount);
        col += orbCol * orbGlow * (0.8 + midVal * 1.5);
        
        vec2 pivot = vec2(xPos, 0.5);
        vec2 pa = uv - pivot, ba = orbCenter - pivot;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
        float threadDist = length(pa - ba * h);
        float thread = 0.0015 / (threadDist + 0.001);
        col += vec3(0.5, 0.9, 1.0) * thread * 0.3;
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
