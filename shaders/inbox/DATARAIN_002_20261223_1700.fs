/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Procedural digital data rain without font textures", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 96.0 }, { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float rand(float n) { return fract(sin(n) * 43758.5453123); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0;
    float audioHigh = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);

    float colID = floor((uv.x + 0.5) * uColumns);
    float speedMult = rand(colID) * 2.0 + 1.0;
    float yOffset = fract(t * speedMult + rand(colID) * 10.0);
    
    float rowID = fract((uv.y + 0.5) - yOffset);
    float drop = step(1.0 - uDensity, rand(colID * 12.34 + floor((uv.y + 0.5 - yOffset) * 20.0)));
    
    float trail = smoothstep(uTailLength, 0.0, rowID) * drop;
    float head = smoothstep(0.05, 0.0, abs(rowID)) * drop;

    vec3 col = vec3(0.0, 0.9, 0.5) * trail + vec3(1.0, 1.0, 1.0) * head * (1.0 + audioHigh * 2.0);
    col *= step(abs(uv.x), 0.5);

    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
