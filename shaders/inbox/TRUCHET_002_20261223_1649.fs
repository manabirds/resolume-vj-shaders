/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Truchet Circuit Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 24.0 }, { "NAME": "uLineWidth", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.01, "MAX": 0.18 }, { "NAME": "uMultiScale", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 st = uv * uScale;
    vec2 ip = floor(st);
    vec2 fp = fract(st);
    
    float h = hash(ip);
    if (h > 0.5) fp.x = 1.0 - fp.x;
    
    float d1 = abs(length(fp) - 0.5);
    float d2 = abs(length(fp - vec2(1.0, 1.0)) - 0.5);
    float d = min(d1, d2);
    
    float line = smoothstep(uLineWidth, 0.0, d);
    float pulse = sin(d * 20.0 - tCircle.x * 10.0) * 0.5 + 0.5;
    
    vec3 col = vec3(0.0, 0.8, 1.0) * line * (0.5 + pulse * 0.5);
    
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 2.0);
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
