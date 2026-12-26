/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Texture-free procedural pixel glyphs descend sparsely down discrete vertical columns with bright leading heads and crisp fading trails floating in wide black negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    float audioMod = shapeAudio(audioHigh);

    float colId = floor((uv.x + 0.5) * uColumns);
    float speedOffset = hash(colId) * 2.0 + 1.0;
    float dropPos = fract(-t * 0.2 * speedOffset + hash(colId * 13.3));
    
    float vertDist = uv.y - (dropPos * 2.0 - 1.0);
    float tail = smoothstep(0.0, uTailLength, -vertDist) * step(vertDist, 0.0);
    float head = smoothstep(0.02, 0.0, abs(vertDist));

    float active = step(hash(colId * 7.7), uDensity);
    
    vec3 emerald = vec3(0.05, 0.95, 0.55);
    vec3 white = vec3(1.0);
    
    vec3 col = emerald * tail * active;
    col += white * head * active * (1.0 + audioMod * 2.0);

    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
        col *= smoothstep(0.02, 0.08, luma);
    }

    gl_FragColor = vec4(col, alpha);
}
