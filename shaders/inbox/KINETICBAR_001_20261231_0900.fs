/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Symmetrical arrays of crisp capsule LED batons hang suspended across a wide pitch-black stage space, articulating in coordinated motorized pivot waves driven by traveling phase offsets.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = vec2(abs(uv.x), uv.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    float audioH = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for(int i = 0; i < 12; i++) {
        if(float(i) >= uBarCount) continue;
        float fi = float(i);
        float xPos = 0.1 + fi * 0.07 * uSpread;
        float tilt = 0.2 * sin(tCircle.x * 2.0 + fi * 0.5);
        vec2 barUV = p - vec2(xPos, 0.0);
        float c = cos(tilt), s = sin(tilt);
        barUV = mat2(c, -s, s, c) * barUV;
        float barSdf = length(barUV - vec2(0.0, clamp(barUV.y, -0.3, 0.3))) - 0.015;
        float glow = smoothstep(0.04, 0.0, barSdf);
        float chase = step(0.7, sin(t * 3.0 + fi * 0.8) * 0.5 + 0.5);
        vec3 barColor = mix(vec3(0.2, 0.8, 1.0), vec3(1.0, 0.9, 0.6), chase);
        col += barColor * glow * (1.0 + audioH * 2.0);
    }
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col * smoothstep(0.02, 0.08, luma), alpha);
}
