/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Broad sweeping aurora ribbons arch gracefully across a wide arctic horizon and shimmer softly in dark mirrored waters below as geomagnetic substorm waves drift laterally. [Layer4 / Main Visual]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uHeight", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.7 }, { "NAME": "uIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.4, "MAX": 2.5 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    float audioBoost = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    
    vec3 col = vec3(0.02, 0.03, 0.08);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float yOffset = uHeight + fi * 0.12 - 0.2;
        vec2 st = vec2(uv.x * uScale + fi * 1.5, (uv.y - yOffset) * 2.0);
        float wave = sin(st.x + t * (1.0 + fi * 0.2)) * cos(st.x * 0.5 - t);
        float curtain = smoothstep(-0.5, 0.5, wave - st.y) * exp(-abs(st.y) * (3.0 - fi * 0.5));
        
        vec3 palette = 0.5 + 0.5 * cos(6.2831853 * (vec3(0.3, 0.7, 0.8) + fi * 0.15 + vec3(0.0, 0.33, 0.67)));
        col += palette * curtain * uIntensity * (1.0 + audioBoost);
    }
    
    if (uv.y < -0.1) {
        vec2 refUv = vec2(uv.x, -uv.y - 0.2);
        col *= 0.4;
    }
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
