/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Symmetrical architectural arrays of high-output stage strobes flash in violent synchronized chases, blasting intense white-hot photon rings that instantly clamp back to black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 8.0, "MIN": 2.0, "MAX": 16.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.785, "MIN": 0.0, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    vec2 p = uv;
    p.x = abs(p.x);
    
    float id = floor(p.y * uScale + t * 2.0);
    float flash = step(1.0 - uStrobeDuty, fract(sin(id * 43.12) * 43758.5453 + t * 4.0));
    flash *= (1.0 + shapeAudio(uAudioLow) * 3.0);
    
    float bar = smoothstep(0.05, 0.0, abs(p.x - 0.35));
    vec3 col = vec3(1.0, 0.95, 0.85) * bar * flash * uGlow;
    col += vec3(0.0, 0.5, 1.0) * bar * (1.0 - flash) * 0.2;
    
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(smoothstep(0.02, 0.08, luma) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
