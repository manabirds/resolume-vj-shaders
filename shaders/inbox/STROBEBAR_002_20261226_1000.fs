/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Architectural arrays of linear stage blinder fixtures fire discrete circular lamp pods in quantized DMX chase patterns across left and right arena wings over pitch black. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.785, "MIN": 0.0, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec2 p = vec2(abs(uv.x), uv.y);
    float aLow = shapeAudio(uAudioLow);
    float aHigh = shapeAudio(uAudioHigh);
    
    mat2 rot = mat2(cos(uBarAngle), -sin(uBarAngle), sin(uBarAngle), cos(uBarAngle));
    vec2 rp = rot * (p - vec2(0.3, 0.0));
    
    float cellId = floor(rp.y * uDotDensity + t * 4.0);
    float cellHash = fract(sin(cellId * 127.1) * 43758.5453);
    float strobe = step(1.0 - uStrobeDuty, fract(cellHash + t * 2.0));
    
    float barLine = smoothstep(0.03, 0.0, abs(rp.x)) * smoothstep(0.5, -0.5, abs(rp.y) - 0.4);
    vec3 col = barLine * strobe * vec3(1.0, 0.9, 0.7) * uGlow * (1.0 + 3.0 * aLow);
    
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
