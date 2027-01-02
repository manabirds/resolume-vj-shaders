/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Rigid upper and lower parabolic stadium truss arches lined with tightly quantized rectangular LED blinder cells fire crisp bilateral strobe ripple bursts across wide pitch-black negative space.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.35, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.05, "MAX": 0.45 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.785398, 6.2831853);
    float bass = shapeAudio(audioBass);
    float high = shapeAudio(audioHigh);
    
    vec2 p = uv * uScale;
    float py = abs(p.y) - 1.2;
    float arch = py - 0.4 * cos(p.x * 1.5 + uBarAngle);
    
    float d = abs(arch);
    float aa = fwidth(d);
    float lineMask = 1.0 - smoothstep(0.0, max(aa * 1.5, 0.04), d);
    
    float cellId = floor((p.x + p.y * uBarAngle) * uDotDensity);
    float cellHash = fract(sin(cellId * 127.1 + floor(t * 4.0)) * 43758.5453);
    float strobePhase = fract(t * 3.0 + cellHash);
    float strobe = step(strobePhase, uStrobeDuty + high * 0.4);
    
    vec3 col = vec3(0.0);
    if (abs(uv.y) > 0.35 && lineMask > 0.0 && strobe > 0.5) {
        col = vec3(0.9, 0.98, 1.0) * (2.0 + bass * 3.0);
        col += vec3(0.0, 0.6, 1.0) * (1.0 / (d + 0.1));
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
