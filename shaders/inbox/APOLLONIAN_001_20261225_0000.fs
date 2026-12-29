/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Apollonian Gasket fractal with glowing tangent-circle rings on pure pitch-black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uFoldOffset", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.5, "MAX": 0.5 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.004, "MAX": 0.04 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * 3.14159265 / 8.0);
    
    float audio = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float rot = t * 0.15;
    mat2 rotMat = mat2(cos(rot), -sin(rot), sin(rot), cos(rot));
    uv = rotMat * uv;
    
    vec2 p = uv;
    float s = 1.0;
    float d = 1e5;
    
    for (int i = 0; i < 7; i++) {
        p = abs(p - floor(p + 0.5) + uFoldOffset * 0.1) * 2.0 - p;
        float dotP = dot(p, p);
        p /= max(dotP, 0.0001);
        s *= 2.0 / max(dotP, 0.0001);
        float dist = (length(p) - 1.0) / s;
        d = min(d, abs(dist));
    }
    
    d -= audio * 0.02;
    float intensity = uGlow / max(d, 0.0001);
    intensity = pow(intensity, 1.2);
    
    vec3 col = vec3(0.0, 1.0, 0.9) * intensity;
    col += vec3(1.0, 0.8, 0.2) * intensity * 0.5;
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
