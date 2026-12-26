/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A diagonal geodesic star-map clusters analytical frequency nodes in 3D orbit, firing crisp traveling signal packets across slender connecting chords over dark space. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 6.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.2, "MAX": 1.2 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    vec3 col = vec3(0.0);
    
    for(int i = 0; i < 6; i++) {
        float fi = float(i);
        vec2 nodePos = vec2(sin(t + fi * 1.047) * 0.5, cos(t * 0.8 + fi * 2.09) * 0.5);
        float d = length(uv - nodePos);
        float nodeGlow = smoothstep(0.05, 0.0, d);
        col += vec3(0.2, 0.8, 1.0) * nodeGlow * uGlow;
        
        for(int j = i + 1; j < 6; j++) {
            float fj = float(j);
            vec2 nodePos2 = vec2(sin(t + fj * 1.047) * 0.5, cos(t * 0.8 + fj * 2.09) * 0.5);
            vec2 pa = uv - nodePos, ba = nodePos2 - nodePos;
            float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-5), 0.0, 1.0);
            float lineDist = length(pa - ba * h);
            float lineGlow = smoothstep(0.015, 0.0, lineDist) * step(length(ba), uLinkDist);
            col += vec3(0.1, 0.4, 0.9) * lineGlow * uGlow;
        }
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
