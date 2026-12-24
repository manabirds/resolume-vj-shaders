/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Freq Network Constellation", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec3 col = vec3(0.0);
    const int MAX_NODES = 8;
    vec2 nodes[MAX_NODES];
    
    for(int i = 0; i < MAX_NODES; ++i) {
        float angle = float(i) * 6.28318 / float(MAX_NODES) + tCircle.x * 0.5;
        float rad = 0.3 + sin(tCircle.y * 2.0 + float(i)) * 0.1;
        nodes[i] = vec2(cos(angle), sin(angle)) * rad * uScale;
        
        float d = length(uv - nodes[i]);
        col += vec3(0.0, 0.8, 1.0) * (0.01 / (d + 0.01)) * uGlow;
    }
    
    for(int i = 0; i < MAX_NODES; ++i) {
        for(int j = i + 1; j < MAX_NODES; ++j) {
            float dist = length(nodes[i] - nodes[j]);
            if (dist < uLinkDist) {
                vec2 pa = uv - nodes[i];
                vec2 ba = nodes[j] - nodes[i];
                float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
                float d = length(pa - ba * h);
                float lineGlow = 0.005 / (d + 0.002);
                col += vec3(0.5, 0.0, 1.0) * lineGlow * uGlow;
            }
        }
    }
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 1.5);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
