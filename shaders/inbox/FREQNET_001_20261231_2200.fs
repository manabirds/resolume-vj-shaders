/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Luminous vertex points float in a distributed web, connected by thin data threads that brighten dynamically in response to audio transients.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uLinkDist", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uPulseSpeed", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioPulse = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.0);
    const int MAX_NODES = 12;
    for (int i = 0; i < MAX_NODES; i++) {
        float angle = float(i) * 0.52359877 + t * 0.2;
        vec2 nodePos = vec2(cos(angle), sin(angle)) * (0.3 + 0.1 * sin(t + float(i)));
        float dist = length(uv - nodePos);
        float node = smoothstep(0.03, 0.005, dist);
        col += vec3(0.0, 0.9, 1.0) * node * (1.0 + audioPulse * 2.0);
    }
    
    float centerMask = smoothstep(0.0, uCenterDim, length(uv));
    col *= centerMask;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
