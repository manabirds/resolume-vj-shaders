/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Plasma Ball Overlay", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uArcCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 10.0 }, { "NAME": "uTurbulence", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.5 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.3, "MAX": 1.2 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    
    const int MAX_ARCS = 10;
    for(int i = 0; i < MAX_ARCS; ++i) {
        if (float(i) >= uArcCount) continue;
        float arcAngle = float(i) * 6.28318 / uArcCount + tCircle.x * 0.2;
        float d = abs(mod(theta - arcAngle + 3.14159, 6.28318) - 3.14159);
        float noiseVal = sin(r * 15.0 - tCircle.y * 5.0 + float(i)) * uTurbulence;
        float arc = smoothstep(0.15, 0.0, d + abs(noiseVal) * 0.1);
        arc /= (r * 2.0 + 0.1);
        col += vec3(0.2, 0.7, 1.0) * arc;
    }
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    col *= (1.0 + audioBoost * 2.0);
    
    float sphereMask = smoothstep(uRadius, uRadius - 0.05, r);
    col *= sphereMask;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
