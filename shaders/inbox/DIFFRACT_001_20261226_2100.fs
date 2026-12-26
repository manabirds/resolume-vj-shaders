/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Fine optical grating lines generate sharp concentric interference fringes that pulse outward into vibrant RGB spectra, keeping the central zone clear.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 10.0, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uCenterDim", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.6 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 spectralDispersion(float x, float disp) {
    return vec3(sin(x - disp), sin(x), sin(x + disp)) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 1.5;
    float r = length(uv);
    float pattern = sin(r * uScale - t * 6.2831853);
    float fringe = pow(abs(pattern), 8.0) * (1.0 + audioBoost);
    vec3 col = spectralDispersion(r * 15.0 - t * 2.0, uDispersion) * fringe * 2.0;
    float centerMask = smoothstep(uCenterDim, uCenterDim + 0.1, r);
    col *= centerMask;
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
