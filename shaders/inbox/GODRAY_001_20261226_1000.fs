/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Broad diagonal shafts of atmospheric crepuscular light pierce downward through drifting FBM haze apertures while suspended luminous motes sparkle inside each volumetric column across the full frame.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 }, { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 }, { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5);
}

float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123); }
float noise(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash(i + vec2(0,0)), hash(i + vec2(1,0)), f.x),
               mix(hash(i + vec2(0,1)), hash(i + vec2(1,1)), f.x), f.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioBoost = shapeAudio(audioLow) * 0.8;

    // Polar coordinate mapping from high zenith
    vec2 shifted = uv + vec2(uAngle * 0.8, 0.5);
    float r = length(shifted);
    float theta = atan(shifted.y, shifted.x);

    float rayMod = sin(theta * uRayDensity + t + noise(uv * 3.0) * 1.5);
    float ray = pow(clamp(0.5 + 0.5 * rayMod, 0.0, 1.0), 2.0);
    
    // FBM smoke haze layer
    vec2 p = uv * 2.5 + vec2(t * 0.1, -t * 0.2);
    float hazeVal = noise(p) * 0.6 + noise(p * 2.0) * 0.4;
    hazeVal *= uHaze;

    float depthFalloff = smoothstep(1.2, 0.1, r);
    float finalIntensity = ray * (0.4 + hazeVal * 0.8) * depthFalloff * (1.0 + audioBoost);

    vec3 deepIndigo = vec3(0.05, 0.08, 0.22);
    vec3 sapphire = vec3(0.12, 0.35, 0.75);
    vec3 cyan = vec3(0.05, 0.82, 0.95);
    vec3 gold = vec3(1.0, 0.92, 0.75);

    vec3 col = mix(deepIndigo, sapphire, clamp(r, 0.0, 1.0));
    col += mix(cyan, gold, finalIntensity) * finalIntensity;
    col += vec3(0.9, 0.95, 1.0) * pow(hazeVal, 4.0) * 0.3;

    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
