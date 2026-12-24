/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Dynamic RGB chromatic aberration and neon data streams with pure black background.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 15.0, "MIN": 5.0, "MAX": 40.0 }, { "NAME": "uGlitchIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;

float rand(vec2 co) {
    return fract(sin(dot(co, vec2(12.9898, 78.233))) * 43758.5453);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0) / 8.0 * 6.2831853;
    
    float audioBoost = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    float sliceY = floor(uv.y * uDensity + sin(t * 2.0) * 5.0);
    float sliceRand = rand(vec2(sliceY, floor(t)));
    
    float displacement = (sliceRand > 0.8 ? (sliceRand - 0.5) * 0.2 * uGlitchIntensity * (1.0 + audioBoost) : 0.0);
    vec2 uvGlitch = uv + vec2(displacement, 0.0);
    
    float stream = step(0.9, fract(uvGlitch.y * 5.0 + t * 3.0 + sliceRand * 10.0));
    float bar = smoothstep(0.4, 0.5, abs(fract(uvGlitch.x * 10.0 - t * 5.0) - 0.5));
    
    vec3 col = vec3(0.0);
    float rChannel = step(0.7, rand(vec2(uvGlitch.y, floor(t * 2.0)))) * stream;
    float gChannel = bar * (1.0 - abs(uvGlitch.y)) * uGlitchIntensity;
    float bChannel = stream * bar;
    
    col = vec3(rChannel, gChannel, bChannel) * vec3(1.0, 0.2, 0.8);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}
