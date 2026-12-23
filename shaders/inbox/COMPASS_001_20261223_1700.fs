/*{
  "ISFVSN": "2.0",
  "CREDIT": "Resolume Arena 7 Expert",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Celestial astrolabe compass with tilted orbital rings.",
  "CATEGORIES": ["Compass", "Overlay"],
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 },
    { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
#define TWO_PI 6.28318530718

float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * TWO_PI;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float ring1 = smoothstep(0.006, 0.002, abs(r - 0.45));
    float ring2 = smoothstep(0.006, 0.002, abs(r - 0.35));
    float ticks = abs(sin(theta * uTicks)) * smoothstep(0.43, 0.46, r) * smoothstep(0.48, 0.45, r);
    
    float audioVal = shapeAudio(uAudioMid);
    
    vec3 col = vec3(1.0, 0.8, 0.2) * (ring1 + ring2);
    col += vec3(0.0, 0.8, 1.0) * ticks * (1.0 + audioVal);
    
    for (int i = 0; i < 4; i++) {
        float fi = float(i);
        float angleOffset = fi * 1.57079 + tCircle.x;
        vec2 orbitUV = mat2(cos(angleOffset), -sin(angleOffset), sin(angleOffset), cos(angleOffset)) * uv;
        orbitUV.y /= (0.3 + uTilt);
        float dOrbit = abs(length(orbitUV) - 0.4);
        float orbit = smoothstep(0.005, 0.001, dOrbit);
        col += vec3(0.9, 0.9, 1.0) * orbit * 0.8;
    }
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
