/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Symmetric glowing stage lighting bars tilt and pulse in rhythmic synchronization along the left and right borders, leaving the center open.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    float audio = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    
    vec2 p = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);
    
    int count = int(uBarCount + 0.5);
    for(int i = 0; i < 12; i++) {
        if(float(i) >= float(count)) continue;
        float fi = float(i);
        float yPos = mix(-0.4, 0.4, fi / max(uBarCount - 1.0, 1.0));
        float tilt = sin(t + fi * 0.5) * 0.2;
        
        vec2 barPos = vec2(uSpread, yPos);
        vec2 d = p - barPos;
        
        float bar = smoothstep(0.02, 0.0, abs(d.y - d.x * tilt)) * smoothstep(0.15, 0.0, abs(d.x - 0.1));
        col += vec3(1.0, 0.8, 0.2) * bar * (1.0 + audio + uStrobe * sin(t * 20.0));
    }
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
