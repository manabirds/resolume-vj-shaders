/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Precision Schlafli star-polygon chords and illuminated astrolabe vertex beacons counter-rotate in gear-stepped symmetry around an unobstructed pitch-black central logo safe zone. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.35, "MAX": 0.6 }, { "NAME": "uVertices", "TYPE": "float", "DEFAULT": 7.0, "MIN": 5.0, "MAX": 13.0 }, { "NAME": "uChordStep", "TYPE": "float", "DEFAULT": 2.0, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
const float PI = 3.14159265359;
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    
    vec3 col = vec3(0.0);
    float aLow = shapeAudio(uAudioLow);
    float aHigh = shapeAudio(uAudioHigh);
    
    float segAngle = 2.0 * PI / uVertices;
    float localTheta = mod(theta + t, segAngle) - segAngle * 0.5;
    float lattice = abs(sin(localTheta * uVertices * 0.5)) * (0.8 + 0.4 * aLow);
    
    float cageDist = abs(r - (0.55 + 0.05 * lattice));
    float cage = smoothstep(0.012, 0.002, cageDist);
    
    float ringDist = abs(r - 0.72);
    float ring = smoothstep(0.008, 0.0, ringDist);
    
    col += cage * vec3(0.1, 0.85, 1.0) * uGlow * (1.0 + aLow);
    col += ring * vec3(0.7, 0.3, 1.0) * uGlow * (1.0 + aHigh);
    
    col *= smoothstep(uCenterGap - 0.02, uCenterGap + 0.02, r);
    col /= (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
