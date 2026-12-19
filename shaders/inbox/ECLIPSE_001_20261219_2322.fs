/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float res = mix(
        mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
        mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x),
        f.y
    );
    return res;
}

float fbm(vec2 p) {
    float v = 0.0;
    float a = 0.5;
    for (int i = 0; i < 4; i++) {
        v += a * noise(p);
        p *= 2.0;
        a *= 0.5;
    }
    return v;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);

    float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProg * 6.2831853;
    vec2 tVec = vec2(cos(t), sin(t));

    float audioBoost = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float radMask = smoothstep(uRadius, uRadius + 0.02, r);

    float swirlAngle = theta + (uSwirl / max(r, 0.05)) - tVec.x * 2.0;
    vec2 polarCoord = vec2(r * 3.0, swirlAngle + tVec.y);
    float n = fbm(polarCoord);

    float coronaFactor = exp(-abs(r - uRadius) * uCorona) * (1.0 + audioBoost * 2.0);
    vec3 col = vec3(0.0);
    
    vec3 cyan = vec3(0.1, 0.8, 1.0);
    vec3 gold = vec3(1.0, 0.7, 0.2);
    vec3 white = vec3(1.0, 1.0, 1.0);

    float diskIntensity = smoothstep(0.2, 0.8, n) * coronaFactor * (1.0 / (r * 0.5 + 0.1));
    col += cyan * diskIntensity * 0.8;
    col += gold * diskIntensity * (0.6 + audioBoost);
    col += white * smoothstep(0.7, 0.95, n) * coronaFactor;

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    col *= radMask;

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
