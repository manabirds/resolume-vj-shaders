/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 0.5, "MAX": 8.0 }, { "NAME": "uTightness", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uSymmetry", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float hash(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
    vec2 i = floor(p);
    vec2 f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(
        mix(hash(i + vec2(0.0, 0.0)), hash(i + vec2(1.0, 0.0)), f.x),
        mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x),
        f.y
    );
}

float ridgedMF(vec2 p) {
    float sum = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        float n = noise(p);
        n = 1.0 - abs(n);
        sum += n * amp;
        p *= 2.0;
        amp *= 0.5;
    }
    return sum;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float loopProg = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProg * 6.2831853;
    vec2 tVec = vec2(cos(t), sin(t));

    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float segmentAngle = 6.2831853 / uSymmetry;
    theta = mod(theta, segmentAngle);
    theta = abs(theta - segmentAngle * 0.5);
    
    vec2 p = vec2(cos(theta), sin(theta)) * r * uScale + tVec * 0.5;
    
    float f = ridgedMF(p);
    f = pow(f, uTightness);
    
    float audioBoost = (uAudioHigh + audioHigh) * 0.5;
    f *= (1.0 + audioBoost * 1.5);
    
    vec3 arcColor = vec3(0.4, 0.7, 1.0) * f;
    vec3 coreColor = vec3(1.0, 1.0, 1.0) * smoothstep(0.6, 0.95, f);
    
    vec3 col = arcColor + coreColor;
    col *= smoothstep(0.5, 0.0, r * 0.8);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }

    gl_FragColor = vec4(col, alpha);
}
